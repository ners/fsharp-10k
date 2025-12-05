namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo836 =
    | Foo of Foo835
    | Bar

[<RequireQualifiedAccess>]
module Foo836 =
    let foo: Foo836 = Foo836.Foo Foo835.foo

    let tryGetFoo (foo: Foo836) : Foo835 option =
        match foo with
        | Foo836.Foo foo -> Some foo
        | Foo836.Bar -> None
