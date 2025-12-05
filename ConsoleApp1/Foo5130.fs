namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5130 =
    | Foo of Foo5129
    | Bar

[<RequireQualifiedAccess>]
module Foo5130 =
    let foo: Foo5130 = Foo5130.Foo Foo5129.foo

    let tryGetFoo (foo: Foo5130) : Foo5129 option =
        match foo with
        | Foo5130.Foo foo -> Some foo
        | Foo5130.Bar -> None
