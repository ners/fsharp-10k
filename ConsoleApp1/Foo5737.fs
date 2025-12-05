namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5737 =
    | Foo of Foo5736
    | Bar

[<RequireQualifiedAccess>]
module Foo5737 =
    let foo: Foo5737 = Foo5737.Foo Foo5736.foo

    let tryGetFoo (foo: Foo5737) : Foo5736 option =
        match foo with
        | Foo5737.Foo foo -> Some foo
        | Foo5737.Bar -> None
