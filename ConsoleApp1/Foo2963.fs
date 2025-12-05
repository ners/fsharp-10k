namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2963 =
    | Foo of Foo2962
    | Bar

[<RequireQualifiedAccess>]
module Foo2963 =
    let foo: Foo2963 = Foo2963.Foo Foo2962.foo

    let tryGetFoo (foo: Foo2963) : Foo2962 option =
        match foo with
        | Foo2963.Foo foo -> Some foo
        | Foo2963.Bar -> None
