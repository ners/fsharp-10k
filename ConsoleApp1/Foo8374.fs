namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8374 =
    | Foo of Foo8373
    | Bar

[<RequireQualifiedAccess>]
module Foo8374 =
    let foo: Foo8374 = Foo8374.Foo Foo8373.foo

    let tryGetFoo (foo: Foo8374) : Foo8373 option =
        match foo with
        | Foo8374.Foo foo -> Some foo
        | Foo8374.Bar -> None
