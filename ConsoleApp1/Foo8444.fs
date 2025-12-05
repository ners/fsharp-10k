namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8444 =
    | Foo of Foo8443
    | Bar

[<RequireQualifiedAccess>]
module Foo8444 =
    let foo: Foo8444 = Foo8444.Foo Foo8443.foo

    let tryGetFoo (foo: Foo8444) : Foo8443 option =
        match foo with
        | Foo8444.Foo foo -> Some foo
        | Foo8444.Bar -> None
