namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8392 =
    | Foo of Foo8391
    | Bar

[<RequireQualifiedAccess>]
module Foo8392 =
    let foo: Foo8392 = Foo8392.Foo Foo8391.foo

    let tryGetFoo (foo: Foo8392) : Foo8391 option =
        match foo with
        | Foo8392.Foo foo -> Some foo
        | Foo8392.Bar -> None
