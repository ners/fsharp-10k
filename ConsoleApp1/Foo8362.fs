namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8362 =
    | Foo of Foo8361
    | Bar

[<RequireQualifiedAccess>]
module Foo8362 =
    let foo: Foo8362 = Foo8362.Foo Foo8361.foo

    let tryGetFoo (foo: Foo8362) : Foo8361 option =
        match foo with
        | Foo8362.Foo foo -> Some foo
        | Foo8362.Bar -> None
