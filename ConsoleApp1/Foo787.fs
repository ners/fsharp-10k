namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo787 =
    | Foo of Foo786
    | Bar

[<RequireQualifiedAccess>]
module Foo787 =
    let foo: Foo787 = Foo787.Foo Foo786.foo

    let tryGetFoo (foo: Foo787) : Foo786 option =
        match foo with
        | Foo787.Foo foo -> Some foo
        | Foo787.Bar -> None
