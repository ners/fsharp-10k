namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo524 =
    | Foo of Foo523
    | Bar

[<RequireQualifiedAccess>]
module Foo524 =
    let foo: Foo524 = Foo524.Foo Foo523.foo

    let tryGetFoo (foo: Foo524) : Foo523 option =
        match foo with
        | Foo524.Foo foo -> Some foo
        | Foo524.Bar -> None
