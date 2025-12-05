namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo183 =
    | Foo of Foo182
    | Bar

[<RequireQualifiedAccess>]
module Foo183 =
    let foo: Foo183 = Foo183.Foo Foo182.foo

    let tryGetFoo (foo: Foo183) : Foo182 option =
        match foo with
        | Foo183.Foo foo -> Some foo
        | Foo183.Bar -> None
