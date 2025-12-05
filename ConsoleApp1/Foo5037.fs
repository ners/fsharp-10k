namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5037 =
    | Foo of Foo5036
    | Bar

[<RequireQualifiedAccess>]
module Foo5037 =
    let foo: Foo5037 = Foo5037.Foo Foo5036.foo

    let tryGetFoo (foo: Foo5037) : Foo5036 option =
        match foo with
        | Foo5037.Foo foo -> Some foo
        | Foo5037.Bar -> None
