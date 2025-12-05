namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5412 =
    | Foo of Foo5411
    | Bar

[<RequireQualifiedAccess>]
module Foo5412 =
    let foo: Foo5412 = Foo5412.Foo Foo5411.foo

    let tryGetFoo (foo: Foo5412) : Foo5411 option =
        match foo with
        | Foo5412.Foo foo -> Some foo
        | Foo5412.Bar -> None
