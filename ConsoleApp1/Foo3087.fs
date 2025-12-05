namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3087 =
    | Foo of Foo3086
    | Bar

[<RequireQualifiedAccess>]
module Foo3087 =
    let foo: Foo3087 = Foo3087.Foo Foo3086.foo

    let tryGetFoo (foo: Foo3087) : Foo3086 option =
        match foo with
        | Foo3087.Foo foo -> Some foo
        | Foo3087.Bar -> None
