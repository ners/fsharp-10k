namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8105 =
    | Foo of Foo8104
    | Bar

[<RequireQualifiedAccess>]
module Foo8105 =
    let foo: Foo8105 = Foo8105.Foo Foo8104.foo

    let tryGetFoo (foo: Foo8105) : Foo8104 option =
        match foo with
        | Foo8105.Foo foo -> Some foo
        | Foo8105.Bar -> None
