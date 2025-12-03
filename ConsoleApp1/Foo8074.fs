namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8074 = Foo of Foo8073 | Bar

[<RequireQualifiedAccess>]
module Foo8074 =
    let foo: Foo8074 = Foo8074.Foo Foo8073.foo
