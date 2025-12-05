namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5186 =
    | Foo of Foo5185
    | Bar

[<RequireQualifiedAccess>]
module Foo5186 =
    let foo: Foo5186 = Foo5186.Foo Foo5185.foo

    let tryGetFoo (foo: Foo5186) : Foo5185 option =
        match foo with
        | Foo5186.Foo foo -> Some foo
        | Foo5186.Bar -> None
