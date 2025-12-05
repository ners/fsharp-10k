namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8232 =
    | Foo of Foo8231
    | Bar

[<RequireQualifiedAccess>]
module Foo8232 =
    let foo: Foo8232 = Foo8232.Foo Foo8231.foo

    let tryGetFoo (foo: Foo8232) : Foo8231 option =
        match foo with
        | Foo8232.Foo foo -> Some foo
        | Foo8232.Bar -> None
