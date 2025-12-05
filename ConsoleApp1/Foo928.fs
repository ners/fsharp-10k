namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo928 =
    | Foo of Foo927
    | Bar

[<RequireQualifiedAccess>]
module Foo928 =
    let foo: Foo928 = Foo928.Foo Foo927.foo

    let tryGetFoo (foo: Foo928) : Foo927 option =
        match foo with
        | Foo928.Foo foo -> Some foo
        | Foo928.Bar -> None
