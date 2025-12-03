namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8939 = Foo of Foo8938 | Bar

[<RequireQualifiedAccess>]
module Foo8939 =
    let foo: Foo8939 = Foo8939.Foo Foo8938.foo
