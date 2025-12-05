namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3110 =
    | Foo of Foo3109
    | Bar

[<RequireQualifiedAccess>]
module Foo3110 =
    let foo: Foo3110 = Foo3110.Foo Foo3109.foo

    let tryGetFoo (foo: Foo3110) : Foo3109 option =
        match foo with
        | Foo3110.Foo foo -> Some foo
        | Foo3110.Bar -> None
