namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo412 =
    | Foo of Foo411
    | Bar

[<RequireQualifiedAccess>]
module Foo412 =
    let foo: Foo412 = Foo412.Foo Foo411.foo

    let tryGetFoo (foo: Foo412) : Foo411 option =
        match foo with
        | Foo412.Foo foo -> Some foo
        | Foo412.Bar -> None
