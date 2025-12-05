namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4362 =
    | Foo of Foo4361
    | Bar

[<RequireQualifiedAccess>]
module Foo4362 =
    let foo: Foo4362 = Foo4362.Foo Foo4361.foo

    let tryGetFoo (foo: Foo4362) : Foo4361 option =
        match foo with
        | Foo4362.Foo foo -> Some foo
        | Foo4362.Bar -> None
