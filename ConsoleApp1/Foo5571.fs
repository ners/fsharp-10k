namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5571 =
    | Foo of Foo5570
    | Bar

[<RequireQualifiedAccess>]
module Foo5571 =
    let foo: Foo5571 = Foo5571.Foo Foo5570.foo

    let tryGetFoo (foo: Foo5571) : Foo5570 option =
        match foo with
        | Foo5571.Foo foo -> Some foo
        | Foo5571.Bar -> None
