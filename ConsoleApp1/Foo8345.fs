namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8345 =
    | Foo of Foo8344
    | Bar

[<RequireQualifiedAccess>]
module Foo8345 =
    let foo: Foo8345 = Foo8345.Foo Foo8344.foo

    let tryGetFoo (foo: Foo8345) : Foo8344 option =
        match foo with
        | Foo8345.Foo foo -> Some foo
        | Foo8345.Bar -> None
