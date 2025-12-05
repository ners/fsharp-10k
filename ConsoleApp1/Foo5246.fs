namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5246 =
    | Foo of Foo5245
    | Bar

[<RequireQualifiedAccess>]
module Foo5246 =
    let foo: Foo5246 = Foo5246.Foo Foo5245.foo

    let tryGetFoo (foo: Foo5246) : Foo5245 option =
        match foo with
        | Foo5246.Foo foo -> Some foo
        | Foo5246.Bar -> None
