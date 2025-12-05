namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5299 =
    | Foo of Foo5298
    | Bar

[<RequireQualifiedAccess>]
module Foo5299 =
    let foo: Foo5299 = Foo5299.Foo Foo5298.foo

    let tryGetFoo (foo: Foo5299) : Foo5298 option =
        match foo with
        | Foo5299.Foo foo -> Some foo
        | Foo5299.Bar -> None
