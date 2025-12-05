namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3197 =
    | Foo of Foo3196
    | Bar

[<RequireQualifiedAccess>]
module Foo3197 =
    let foo: Foo3197 = Foo3197.Foo Foo3196.foo

    let tryGetFoo (foo: Foo3197) : Foo3196 option =
        match foo with
        | Foo3197.Foo foo -> Some foo
        | Foo3197.Bar -> None
