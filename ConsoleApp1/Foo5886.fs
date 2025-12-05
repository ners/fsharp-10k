namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5886 =
    | Foo of Foo5885
    | Bar

[<RequireQualifiedAccess>]
module Foo5886 =
    let foo: Foo5886 = Foo5886.Foo Foo5885.foo

    let tryGetFoo (foo: Foo5886) : Foo5885 option =
        match foo with
        | Foo5886.Foo foo -> Some foo
        | Foo5886.Bar -> None
