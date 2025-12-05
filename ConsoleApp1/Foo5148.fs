namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5148 =
    | Foo of Foo5147
    | Bar

[<RequireQualifiedAccess>]
module Foo5148 =
    let foo: Foo5148 = Foo5148.Foo Foo5147.foo

    let tryGetFoo (foo: Foo5148) : Foo5147 option =
        match foo with
        | Foo5148.Foo foo -> Some foo
        | Foo5148.Bar -> None
