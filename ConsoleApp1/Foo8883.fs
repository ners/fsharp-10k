namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8883 =
    | Foo of Foo8882
    | Bar

[<RequireQualifiedAccess>]
module Foo8883 =
    let foo: Foo8883 = Foo8883.Foo Foo8882.foo

    let tryGetFoo (foo: Foo8883) : Foo8882 option =
        match foo with
        | Foo8883.Foo foo -> Some foo
        | Foo8883.Bar -> None
