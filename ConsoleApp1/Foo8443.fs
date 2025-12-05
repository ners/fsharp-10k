namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8443 =
    | Foo of Foo8442
    | Bar

[<RequireQualifiedAccess>]
module Foo8443 =
    let foo: Foo8443 = Foo8443.Foo Foo8442.foo

    let tryGetFoo (foo: Foo8443) : Foo8442 option =
        match foo with
        | Foo8443.Foo foo -> Some foo
        | Foo8443.Bar -> None
