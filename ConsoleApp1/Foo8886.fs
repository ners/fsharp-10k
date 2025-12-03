namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8886 = Foo of Foo8885 | Bar

[<RequireQualifiedAccess>]
module Foo8886 =
    let foo: Foo8886 = Foo8886.Foo Foo8885.foo
