namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6928 =
    | Foo of Foo6927
    | Bar

[<RequireQualifiedAccess>]
module Foo6928 =
    let foo: Foo6928 = Foo6928.Foo Foo6927.foo

    let tryGetFoo (foo: Foo6928) : Foo6927 option =
        match foo with
        | Foo6928.Foo foo -> Some foo
        | Foo6928.Bar -> None
