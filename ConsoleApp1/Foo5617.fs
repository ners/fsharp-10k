namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5617 =
    | Foo of Foo5616
    | Bar

[<RequireQualifiedAccess>]
module Foo5617 =
    let foo: Foo5617 = Foo5617.Foo Foo5616.foo

    let tryGetFoo (foo: Foo5617) : Foo5616 option =
        match foo with
        | Foo5617.Foo foo -> Some foo
        | Foo5617.Bar -> None
