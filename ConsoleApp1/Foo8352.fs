namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8352 =
    | Foo of Foo8351
    | Bar

[<RequireQualifiedAccess>]
module Foo8352 =
    let foo: Foo8352 = Foo8352.Foo Foo8351.foo

    let tryGetFoo (foo: Foo8352) : Foo8351 option =
        match foo with
        | Foo8352.Foo foo -> Some foo
        | Foo8352.Bar -> None
