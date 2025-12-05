namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo569 =
    | Foo of Foo568
    | Bar

[<RequireQualifiedAccess>]
module Foo569 =
    let foo: Foo569 = Foo569.Foo Foo568.foo

    let tryGetFoo (foo: Foo569) : Foo568 option =
        match foo with
        | Foo569.Foo foo -> Some foo
        | Foo569.Bar -> None
