namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9928 =
    | Foo of Foo9927
    | Bar

[<RequireQualifiedAccess>]
module Foo9928 =
    let foo: Foo9928 = Foo9928.Foo Foo9927.foo

    let tryGetFoo (foo: Foo9928) : Foo9927 option =
        match foo with
        | Foo9928.Foo foo -> Some foo
        | Foo9928.Bar -> None
