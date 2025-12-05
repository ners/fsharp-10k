namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5928 =
    | Foo of Foo5927
    | Bar

[<RequireQualifiedAccess>]
module Foo5928 =
    let foo: Foo5928 = Foo5928.Foo Foo5927.foo

    let tryGetFoo (foo: Foo5928) : Foo5927 option =
        match foo with
        | Foo5928.Foo foo -> Some foo
        | Foo5928.Bar -> None
