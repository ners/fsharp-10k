namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5835 =
    | Foo of Foo5834
    | Bar

[<RequireQualifiedAccess>]
module Foo5835 =
    let foo: Foo5835 = Foo5835.Foo Foo5834.foo

    let tryGetFoo (foo: Foo5835) : Foo5834 option =
        match foo with
        | Foo5835.Foo foo -> Some foo
        | Foo5835.Bar -> None
