namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8856 =
    | Foo of Foo8855
    | Bar

[<RequireQualifiedAccess>]
module Foo8856 =
    let foo: Foo8856 = Foo8856.Foo Foo8855.foo

    let tryGetFoo (foo: Foo8856) : Foo8855 option =
        match foo with
        | Foo8856.Foo foo -> Some foo
        | Foo8856.Bar -> None
