namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5119 =
    | Foo of Foo5118
    | Bar

[<RequireQualifiedAccess>]
module Foo5119 =
    let foo: Foo5119 = Foo5119.Foo Foo5118.foo

    let tryGetFoo (foo: Foo5119) : Foo5118 option =
        match foo with
        | Foo5119.Foo foo -> Some foo
        | Foo5119.Bar -> None
