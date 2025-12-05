namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5573 =
    | Foo of Foo5572
    | Bar

[<RequireQualifiedAccess>]
module Foo5573 =
    let foo: Foo5573 = Foo5573.Foo Foo5572.foo

    let tryGetFoo (foo: Foo5573) : Foo5572 option =
        match foo with
        | Foo5573.Foo foo -> Some foo
        | Foo5573.Bar -> None
