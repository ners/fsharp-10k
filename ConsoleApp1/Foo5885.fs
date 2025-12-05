namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5885 =
    | Foo of Foo5884
    | Bar

[<RequireQualifiedAccess>]
module Foo5885 =
    let foo: Foo5885 = Foo5885.Foo Foo5884.foo

    let tryGetFoo (foo: Foo5885) : Foo5884 option =
        match foo with
        | Foo5885.Foo foo -> Some foo
        | Foo5885.Bar -> None
