namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo896 =
    | Foo of Foo895
    | Bar

[<RequireQualifiedAccess>]
module Foo896 =
    let foo: Foo896 = Foo896.Foo Foo895.foo

    let tryGetFoo (foo: Foo896) : Foo895 option =
        match foo with
        | Foo896.Foo foo -> Some foo
        | Foo896.Bar -> None
