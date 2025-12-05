namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5362 =
    | Foo of Foo5361
    | Bar

[<RequireQualifiedAccess>]
module Foo5362 =
    let foo: Foo5362 = Foo5362.Foo Foo5361.foo

    let tryGetFoo (foo: Foo5362) : Foo5361 option =
        match foo with
        | Foo5362.Foo foo -> Some foo
        | Foo5362.Bar -> None
