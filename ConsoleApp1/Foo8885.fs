namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8885 = Foo of Foo8884 | Bar

[<RequireQualifiedAccess>]
module Foo8885 =
    let foo: Foo8885 = Foo8885.Foo Foo8884.foo
