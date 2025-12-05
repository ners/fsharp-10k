namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8412 =
    | Foo of Foo8411
    | Bar

[<RequireQualifiedAccess>]
module Foo8412 =
    let foo: Foo8412 = Foo8412.Foo Foo8411.foo

    let tryGetFoo (foo: Foo8412) : Foo8411 option =
        match foo with
        | Foo8412.Foo foo -> Some foo
        | Foo8412.Bar -> None
