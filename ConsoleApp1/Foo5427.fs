namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5427 =
    | Foo of Foo5426
    | Bar

[<RequireQualifiedAccess>]
module Foo5427 =
    let foo: Foo5427 = Foo5427.Foo Foo5426.foo

    let tryGetFoo (foo: Foo5427) : Foo5426 option =
        match foo with
        | Foo5427.Foo foo -> Some foo
        | Foo5427.Bar -> None
