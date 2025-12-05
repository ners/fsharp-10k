namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8960 =
    | Foo of Foo8959
    | Bar

[<RequireQualifiedAccess>]
module Foo8960 =
    let foo: Foo8960 = Foo8960.Foo Foo8959.foo

    let tryGetFoo (foo: Foo8960) : Foo8959 option =
        match foo with
        | Foo8960.Foo foo -> Some foo
        | Foo8960.Bar -> None
