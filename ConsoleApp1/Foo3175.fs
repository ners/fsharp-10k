namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3175 =
    | Foo of Foo3174
    | Bar

[<RequireQualifiedAccess>]
module Foo3175 =
    let foo: Foo3175 = Foo3175.Foo Foo3174.foo

    let tryGetFoo (foo: Foo3175) : Foo3174 option =
        match foo with
        | Foo3175.Foo foo -> Some foo
        | Foo3175.Bar -> None
