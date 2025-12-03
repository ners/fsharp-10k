namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8869 = Foo of Foo8868 | Bar

[<RequireQualifiedAccess>]
module Foo8869 =
    let foo: Foo8869 = Foo8869.Foo Foo8868.foo
