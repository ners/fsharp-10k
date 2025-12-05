namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3198 =
    | Foo of Foo3197
    | Bar

[<RequireQualifiedAccess>]
module Foo3198 =
    let foo: Foo3198 = Foo3198.Foo Foo3197.foo

    let tryGetFoo (foo: Foo3198) : Foo3197 option =
        match foo with
        | Foo3198.Foo foo -> Some foo
        | Foo3198.Bar -> None
