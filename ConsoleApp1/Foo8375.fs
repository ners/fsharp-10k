namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8375 =
    | Foo of Foo8374
    | Bar

[<RequireQualifiedAccess>]
module Foo8375 =
    let foo: Foo8375 = Foo8375.Foo Foo8374.foo

    let tryGetFoo (foo: Foo8375) : Foo8374 option =
        match foo with
        | Foo8375.Foo foo -> Some foo
        | Foo8375.Bar -> None
