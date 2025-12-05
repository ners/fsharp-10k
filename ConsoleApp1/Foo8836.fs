namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8836 =
    | Foo of Foo8835
    | Bar

[<RequireQualifiedAccess>]
module Foo8836 =
    let foo: Foo8836 = Foo8836.Foo Foo8835.foo

    let tryGetFoo (foo: Foo8836) : Foo8835 option =
        match foo with
        | Foo8836.Foo foo -> Some foo
        | Foo8836.Bar -> None
