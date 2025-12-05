namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo228 =
    | Foo of Foo227
    | Bar

[<RequireQualifiedAccess>]
module Foo228 =
    let foo: Foo228 = Foo228.Foo Foo227.foo

    let tryGetFoo (foo: Foo228) : Foo227 option =
        match foo with
        | Foo228.Foo foo -> Some foo
        | Foo228.Bar -> None
