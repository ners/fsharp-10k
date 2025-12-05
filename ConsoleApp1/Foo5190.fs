namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5190 =
    | Foo of Foo5189
    | Bar

[<RequireQualifiedAccess>]
module Foo5190 =
    let foo: Foo5190 = Foo5190.Foo Foo5189.foo

    let tryGetFoo (foo: Foo5190) : Foo5189 option =
        match foo with
        | Foo5190.Foo foo -> Some foo
        | Foo5190.Bar -> None
