namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8940 = Foo of Foo8939 | Bar

[<RequireQualifiedAccess>]
module Foo8940 =
    let foo: Foo8940 = Foo8940.Foo Foo8939.foo
