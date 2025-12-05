namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8398 =
    | Foo of Foo8397
    | Bar

[<RequireQualifiedAccess>]
module Foo8398 =
    let foo: Foo8398 = Foo8398.Foo Foo8397.foo

    let tryGetFoo (foo: Foo8398) : Foo8397 option =
        match foo with
        | Foo8398.Foo foo -> Some foo
        | Foo8398.Bar -> None
