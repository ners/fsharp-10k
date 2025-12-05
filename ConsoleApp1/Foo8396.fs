namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8396 =
    | Foo of Foo8395
    | Bar

[<RequireQualifiedAccess>]
module Foo8396 =
    let foo: Foo8396 = Foo8396.Foo Foo8395.foo

    let tryGetFoo (foo: Foo8396) : Foo8395 option =
        match foo with
        | Foo8396.Foo foo -> Some foo
        | Foo8396.Bar -> None
