namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5104 =
    | Foo of Foo5103
    | Bar

[<RequireQualifiedAccess>]
module Foo5104 =
    let foo: Foo5104 = Foo5104.Foo Foo5103.foo

    let tryGetFoo (foo: Foo5104) : Foo5103 option =
        match foo with
        | Foo5104.Foo foo -> Some foo
        | Foo5104.Bar -> None
