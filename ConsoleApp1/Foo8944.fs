namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8944 = Foo of Foo8943 | Bar

[<RequireQualifiedAccess>]
module Foo8944 =
    let foo: Foo8944 = Foo8944.Foo Foo8943.foo
