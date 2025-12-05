namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8869 =
    | Foo of Foo8868
    | Bar

[<RequireQualifiedAccess>]
module Foo8869 =
    let foo: Foo8869 = Foo8869.Foo Foo8868.foo

    let tryGetFoo (foo: Foo8869) : Foo8868 option =
        match foo with
        | Foo8869.Foo foo -> Some foo
        | Foo8869.Bar -> None
